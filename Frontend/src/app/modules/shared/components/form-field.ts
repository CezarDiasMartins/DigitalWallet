import { Directive, input, signal } from '@angular/core';
import { ControlValueAccessor } from '@angular/forms';

@Directive({ standalone: true })
export abstract class FormField<T> implements ControlValueAccessor {
  readonly label = input.required<string>();
  readonly placeholder = input('');
  readonly hint = input('');
  readonly error = input('');

  protected readonly value = signal<T | null>(null);
  protected readonly disabled = signal(false);
  protected onTouched = () => {};
  private onChange: (value: T | null) => void = () => {};

  writeValue(value: T | null): void {
    this.value.set(value);
  }

  registerOnChange(fn: (value: T | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(disabled: boolean): void {
    this.disabled.set(disabled);
  }

  protected update(value: T | null): void {
    this.value.set(value);
    this.onChange(value);
  }
}