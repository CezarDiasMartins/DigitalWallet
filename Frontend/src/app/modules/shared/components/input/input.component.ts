import { Component, forwardRef, input } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { FormField } from '../form-field';

@Component({
  standalone: true,
  selector: 'app-input',
  templateUrl: './input.component.html',
  styleUrl: './input.component.scss',
  providers: [
    { provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => InputComponent), multi: true }
  ]
})
export class InputComponent extends FormField<string> {
  readonly type = input<'text' | 'search' | 'email' | 'password' | 'tel' | 'url' | 'date'>('text');
  readonly maxLength = input<number>();
}