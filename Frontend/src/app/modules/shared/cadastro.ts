import { DestroyRef, Directive, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { errorMessage, WalletApiService } from './services/wallet-api.service';

type Mode = 'incluir' | 'editar' | 'visualizar' | 'excluir' | 'imprimir';

const timestamp = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short',
  timeStyle: 'medium',
  timeZone: 'UTC',
});

@Directive({ standalone: true })
export abstract class Cadastro {
  private readonly router = inject(Router);
  protected readonly destroyRef = inject(DestroyRef);
  protected readonly api = inject(WalletApiService);
  protected readonly mode: Mode = inject(ActivatedRoute).snapshot.data['mode'];
  protected readonly isForm = this.mode === 'incluir' || this.mode === 'editar';
  protected readonly busy = signal(false);
  protected readonly failure = signal('');
  protected readonly errorMessage = errorMessage;
  protected abstract readonly back: string;
  readonly id = input<string>();

  protected registeredAt(value: string): string {
    return timestamp.format(new Date(value)) + ' UTC';
  }

  protected submit(request: Observable<void>, message: string): void {
    if (this.busy() || (!this.isForm && this.mode !== 'excluir')) return;
    this.busy.set(true);
    this.failure.set('');
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        void this.router.navigate([this.back], {
          queryParamsHandling: 'preserve',
          info: { message, created: this.mode === 'incluir' },
        });
      },
      error: (error) => {
        this.failure.set(errorMessage(error));
        this.busy.set(false);
      },
    });
  }
}