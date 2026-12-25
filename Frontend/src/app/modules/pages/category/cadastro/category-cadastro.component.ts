import { Component } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { of, tap } from 'rxjs';
import { Cadastro } from '../../../shared/cadastro';
import { IconComponent } from '../../../shared/components/icon/icon.component';
import { InputComponent } from '../../../shared/components/input/input.component';
import { NoticeComponent } from '../../../shared/components/notice/notice.component';
import { SelectComponent } from '../../../shared/components/select/select.component';
import { recordId, types } from '../../../shared/wallet';

@Component({
  standalone: true,
  selector: 'app-category-cadastro',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    IconComponent,
    InputComponent,
    NoticeComponent,
    SelectComponent,
  ],
  templateUrl: './category-cadastro.component.html',
  styleUrl: './category-cadastro.component.scss',
})
export class CategoryCadastroComponent extends Cadastro {
  protected readonly back = '/categoria';
  protected readonly types = types;
  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)],
    }),
    type: new FormControl<'E' | 'S' | null>(
      { value: null, disabled: this.mode === 'editar' },
      Validators.required,
    ),
  });

  protected readonly category = rxResource({
    params: () => ({ id: this.id() }),
    stream: ({ params }) => {
      this.failure.set('');
      if (this.mode === 'incluir') return of(null);
      return this.api.category(recordId(params.id)).pipe(
        tap(({ name, type }) => {
          if (this.isForm) this.form.reset({ name, type });
        }),
      );
    },
  });

  protected save(): void {
    if (!this.isForm || this.busy() || !this.category.hasValue()) return;
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const name = this.form.controls.name.value.trim();
    const type = this.form.controls.type.value;
    const item = this.category.value();
    if (this.mode === 'editar' && item)
      this.submit(this.api.updateCategory(item.id, name), 'Categoria atualizada.');
    else if (this.mode === 'incluir' && type)
      this.submit(this.api.createCategory({ name, type }), 'Categoria cadastrada.');
  }

  protected remove(): void {
    const item = this.category.value();
    if (this.mode === 'excluir' && item)
      this.submit(this.api.deleteCategory(item.id), 'Categoria excluída.');
  }
}