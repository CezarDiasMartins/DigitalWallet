import { Component, computed, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputComponent } from '../../shared/components/input/input.component';
import { InputNumberComponent } from '../../shared/components/input-number/input-number.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';
import { SelectComponent } from '../../shared/components/select/select.component';
import { IconComponent } from '../../shared/components/icon/icon.component';
import { NoticeComponent } from '../../shared/components/notice/notice.component';
import { currency } from '../../shared/wallet';

@Component({
  standalone: true,
  imports: [
    ReactiveFormsModule,
    InputComponent,
    InputNumberComponent,
    SelectComponent,
    PaginationComponent,
    IconComponent,
    NoticeComponent,
  ],
  selector: 'app-components-demo',
  templateUrl: './components-demo.component.html',
  styleUrl: './components-demo.component.scss',
})
export class ComponentsDemoComponent {
  protected readonly currency = currency;
  protected readonly message = signal('');

  protected readonly categories = [
    { value: 1, label: 'Alimentação', icon: 'cart' },
    { value: 2, label: 'Transporte', icon: 'car' },
    { value: 3, label: 'Moradia', icon: 'home' },
    { value: 4, label: 'Saúde', icon: 'heart' },
    { value: 5, label: 'Lazer', icon: 'ticket' },
  ];

  protected readonly form = new FormGroup({
    description: new FormControl('Café da manhã', [Validators.required, Validators.pattern(/\S/)]),
    categoryId: new FormControl(1, Validators.required),
    quantity: new FormControl(2, [Validators.required, Validators.min(1)]),
    unitPrice: new FormControl(18.9, [Validators.required, Validators.min(0.01)]),
  });

  protected readonly transactions = signal([
    { description: 'Supermercado', categoryId: 1, quantity: 1, total: 248.75 },
    { description: 'Combustível', categoryId: 2, quantity: 1, total: 150 },
    { description: 'Internet', categoryId: 3, quantity: 1, total: 99.9 },
    { description: 'Farmácia', categoryId: 4, quantity: 3, total: 67.5 },
    { description: 'Cinema', categoryId: 5, quantity: 2, total: 64 },
    { description: 'Feira', categoryId: 1, quantity: 1, total: 45.6 },
    { description: 'Estacionamento', categoryId: 2, quantity: 2, total: 24 },
    { description: 'Conta de luz', categoryId: 3, quantity: 1, total: 175.28 },
    { description: 'Show', categoryId: 5, quantity: 2, total: 180 },
    { description: 'Almoço', categoryId: 1, quantity: 3, total: 89.7 },
    { description: 'Consulta', categoryId: 4, quantity: 1, total: 120 },
    { description: 'Ônibus', categoryId: 2, quantity: 4, total: 20 },
    { description: 'Padaria', categoryId: 1, quantity: 1, total: 22.35 },
    { description: 'Aluguel', categoryId: 3, quantity: 1, total: 1250 },
    { description: 'Teatro', categoryId: 5, quantity: 2, total: 110 },
    { description: 'Exames', categoryId: 4, quantity: 1, total: 96.3 },
    { description: 'Restaurante', categoryId: 1, quantity: 2, total: 160 },
    { description: 'Táxi', categoryId: 2, quantity: 1, total: 37.9 },
  ]);
  protected readonly pageSize = 5;
  protected readonly page = signal(1);
  protected readonly offset = computed(() => (this.page() - 1) * this.pageSize);
  protected readonly rows = computed(() =>
    this.transactions()
      .slice(this.offset(), this.offset() + this.pageSize)
      .map((item) => ({
        ...item,
        category: this.categories.find((category) => category.value === item.categoryId)!,
      })),
  );

  protected get total(): number {
    const { quantity, unitPrice } = this.form.getRawValue();
    return (Math.round((unitPrice ?? 0) * 100) * (quantity ?? 0)) / 100;
  }

  protected add(): void {
    const { description, categoryId, quantity } = this.form.getRawValue();
    if (this.form.invalid || !description || !categoryId || !quantity) {
      this.form.markAllAsTouched();
      return;
    }
    const entry = { description: description.trim(), categoryId, quantity, total: this.total };
    this.transactions.update((items) => [entry, ...items]);
    this.message.set('Transação adicionada à lista de exemplo.');
    this.page.set(1);
    this.form.reset({ categoryId: 1, description: '', quantity: 1, unitPrice: null });
  }
}