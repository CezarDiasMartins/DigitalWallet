import { Component } from '@angular/core';
import { rxResource, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin, map, of, switchMap } from 'rxjs';
import { Cadastro } from '../../../shared/cadastro';
import { IconComponent } from '../../../shared/components/icon/icon.component';
import { InputComponent } from '../../../shared/components/input/input.component';
import { InputNumberComponent } from '../../../shared/components/input-number/input-number.component';
import { NoticeComponent } from '../../../shared/components/notice/notice.component';
import { SelectComponent, SelectOption } from '../../../shared/components/select/select.component';
import { Category, Transaction, errorMessage } from '../../../shared/services/wallet-api.service';
import { currency, recordId } from '../../../shared/wallet';

interface TransactionData {
  transaction: Transaction | null;
  options: SelectOption[];
  category?: Category;
}

@Component({
  standalone: true,
  selector: 'app-transaction-cadastro',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    IconComponent,
    InputComponent,
    InputNumberComponent,
    NoticeComponent,
    SelectComponent,
  ],
  templateUrl: './transaction-cadastro.component.html',
  styleUrl: './transaction-cadastro.component.scss',
})
export class TransactionCadastroComponent extends Cadastro {
  protected readonly back = '/';
  protected readonly currency = currency;
  protected readonly form = new FormGroup({
    title: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(150)],
    }),
    categoryId: new FormControl<number | null>(null, Validators.required),
    value: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(0.01),
      Validators.pattern(/^\d{1,16}(\.\d{1,2})?$/),
    ]),
  });

  protected readonly data = rxResource<TransactionData, { id?: string }>({
    params: () => ({ id: this.id() }),
    stream: ({ params }) => {
      this.failure.set('');
      if (!this.isForm) {
        return this.api
          .transaction(recordId(params.id))
          .pipe(
            switchMap((transaction) =>
              this.api
                .category(transaction.categoryId)
                .pipe(map((category) => ({ transaction, category, options: [] }))),
            ),
          );
      }
      return forkJoin({
        categories: this.api.categories(),
        transaction: this.mode === 'editar' ? this.api.transaction(recordId(params.id)) : of(null),
      }).pipe(
        map(({ categories, transaction }) => {
          if (transaction) this.form.reset(transaction);
          const options = categories.map((item) => ({
            value: item.id,
            label: item.name + (item.type === 'E' ? ' · Entrada' : ' · Saída'),
          }));
          return { transaction, options };
        }),
      );
    },
  });

  protected save(): void {
    if (!this.isForm || this.busy() || !this.data.hasValue()) return;
    const { title, value, categoryId } = this.form.getRawValue();
    if (this.form.invalid || value === null || categoryId === null) {
      this.form.markAllAsTouched();
      return;
    }
    const payload = { title: title.trim(), value, categoryId };
    const item = this.data.value().transaction;
    if (this.mode === 'editar' && item) {
      this.submit(this.api.updateTransaction(item.id, payload), 'Transação atualizada.');
    } else if (this.mode === 'incluir') {
      this.submit(this.api.createTransaction(payload), 'Transação cadastrada.');
    }
  }

  protected remove(): void {
    const transaction = this.data.value()?.transaction;
    if (this.mode === 'excluir' && transaction)
      this.submit(this.api.deleteTransaction(transaction.id), 'Transação excluída.');
  }

  protected print(): void {
    window.print();
  }

  protected download(): void {
    const id = this.data.value()?.transaction?.id;
    if (!id || this.mode !== 'imprimir' || this.busy()) return;
    this.busy.set(true);
    this.failure.set('');
    this.api
      .receipt(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (pdf) => {
          const link = document.createElement('a');
          link.href = URL.createObjectURL(pdf);
          link.download = 'comprovante-' + id + '.pdf';
          link.click();
          setTimeout(() => URL.revokeObjectURL(link.href), 1000);
          this.busy.set(false);
        },
        error: (error) => {
          this.failure.set('Não foi possível baixar o PDF. ' + errorMessage(error));
          this.busy.set(false);
        },
      });
  }
}