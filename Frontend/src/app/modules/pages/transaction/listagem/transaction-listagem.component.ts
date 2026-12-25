import { Component, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { IconComponent } from '../../../shared/components/icon/icon.component';
import { NoticeComponent } from '../../../shared/components/notice/notice.component';
import { PaginationComponent } from '../../../shared/components/pagination/pagination.component';
import { injectListagem } from '../../../shared/listagem';
import { errorMessage, WalletApiService } from '../../../shared/services/wallet-api.service';
import { currency, date } from '../../../shared/wallet';

@Component({
  standalone: true,
  selector: 'app-transaction-listagem',
  imports: [RouterLink, IconComponent, NoticeComponent, PaginationComponent],
  templateUrl: './transaction-listagem.component.html',
  styleUrl: './transaction-listagem.component.scss',
})
export class TransactionListagemComponent {
  private readonly api = inject(WalletApiService);
  protected readonly list = injectListagem((page, size) => this.api.listTransactions(page, size));
  protected readonly actions = [
    { path: '/visualizar', label: 'Visualizar', icon: 'eye' },
    { path: '/imprimir', label: 'Imprimir', icon: 'print' },
    { path: '/editar', label: 'Editar', icon: 'edit' },
    { path: '/excluir', label: 'Excluir', icon: 'delete' },
  ] as const;
  protected readonly date = date;
  protected readonly errorMessage = errorMessage;
  protected readonly hidden = signal(false);
  protected readonly currency = currency;
  protected readonly balance = rxResource({ stream: () => this.api.balance() });
  protected readonly categories = rxResource({
    stream: () =>
      this.api.categories().pipe(map((items) => new Map(items.map((item) => [item.id, item])))),
  });

  protected retry(): void {
    this.list.records.reload();
    this.categories.reload();
    this.balance.reload();
  }
}