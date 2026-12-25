import { Component, forwardRef, input, linkedSignal, numberAttribute, signal } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { FormField } from '../form-field';

function decimalPlaces(value: unknown): number {
  return Math.min(100, Math.max(0, Math.trunc(numberAttribute(value, 0))));
}

@Component({
  standalone: true,
  selector: 'app-input-number',
  templateUrl: './input-number.component.html',
  styleUrl: './input-number.component.scss',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => InputNumberComponent),
      multi: true,
    }
  ]
})
export class InputNumberComponent extends FormField<number> {
  readonly precision = input(0, { transform: decimalPlaces });
  readonly prefix = input('');

  // A edição preserva valores parciais, como "-" e "8,", até o campo perder o foco.
  protected readonly display = linkedSignal(() => this.format());
  protected readonly integerWarning = signal(false);

  protected edit(field: HTMLInputElement): void {
    const previous = this.display();
    const raw = field.value;
    // Após a vírgula, não incorpore os próximos dígitos à parte inteira.
    const appending = raw.startsWith(previous) && raw.length === previous.length + 1;
    const rejectFraction = !this.precision() && appending && (/[.,]$/.test(raw) || this.integerWarning());
    this.integerWarning.set(rejectFraction);

    const text = rejectFraction ? null : this.normalize(raw);
    const number = text && text !== '-' ? Number(text.replace(',', '.')) : null;

    if (text !== null && (number === null || Number.isFinite(number))) {
      this.update(number);
      this.display.set(text);
    }

    if (raw !== this.display()) {
      const caret = Math.max(
        0,
        (field.selectionStart ?? raw.length) + this.display().length - raw.length,
      );
      field.value = this.display();
      field.setSelectionRange(caret, caret);
    }
  }

  protected finish(): void {
    this.integerWarning.set(false);
    this.display.set(this.format());
    this.onTouched();
  }

  private normalize(raw: string): string | null {
    let text = raw.trim();
    if (this.prefix() && text.startsWith(this.prefix()))
      text = text.slice(this.prefix().length).trim();
    // Aceita também a colagem de um valor formatado, como 1.234,56.
    if (/^-?\d{1,3}(\.\d{3})+,\d*$/.test(text))
      text = text.replaceAll('.', '');
    if (!/^-?\d*([,.]\d*)?$/.test(text))
      return null;

    const [integer, fraction] = text.split(/[,.]/);
    if (!this.precision() || fraction === undefined)
      return integer;

    const whole = integer === '-' ? '-0' : integer || '0';
    return whole + ',' + fraction.slice(0, this.precision());
  }

  private format(): string {
    const value = this.value();
    if (value === null || !Number.isFinite(value))
      return '';
    return value.toLocaleString('pt-BR', {
      useGrouping: false,
      minimumFractionDigits: this.precision(),
      maximumFractionDigits: this.precision(),
    });
  }
}