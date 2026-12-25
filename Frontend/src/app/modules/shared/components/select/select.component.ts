import { Component, forwardRef, input } from '@angular/core';
import { FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { FormField } from '../form-field';

export interface SelectOption {
  label: string;
  value: string | number;
}

@Component({
  standalone: true,
  selector: 'app-select',
  imports: [FormsModule],
  templateUrl: './select.component.html',
  styleUrl: './select.component.scss',
  providers: [
    { provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => SelectComponent), multi: true },
  ],
})
export class SelectComponent extends FormField<SelectOption['value']> {
  readonly options = input.required<readonly SelectOption[]>();
}