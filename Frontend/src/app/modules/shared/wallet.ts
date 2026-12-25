export const currency = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
});

const shortDate = new Intl.DateTimeFormat('pt-BR');
export const date = (value: string) => shortDate.format(new Date(value));

export const types = [
  { value: 'E', label: 'Entrada' },
  { value: 'S', label: 'Saída' },
] as const;

export function recordId(value: string | undefined): number {
  if (!value || !/^[1-9]\d*$/.test(value) || Number(value) > 2147483647) {
    throw new RangeError('Identificador inválido.');
  }
  return Number(value);
}