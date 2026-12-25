import { Component, input } from '@angular/core';

const paths = {
  add: 'M12 5v14M5 12h14',
  back: 'M20 12H4m7-7-7 7 7 7',
  edit: 'M15 5l4 4M4 20l4.5-1L21 6.5a2 2 0 0 0 0-3l-.5-.5a2 2 0 0 0-3 0L5 15.5 4 20Z',
  delete: 'M3 6h18M9 6V3h6v3M5 6l1 15h12l1-15m-9 4v7m4-7v7',
  print: 'M6 8V3h12v5M6 17H3V9a1 1 0 0 1 1-1h16a1 1 0 0 1 1 1v8h-3M6 14h12v7H6zM17 11h1',
  download: 'M12 3v12m-5-5 5 5 5-5M4 15v5h16v-5',
  check: 'm5 12 4 4L19 6',
  alert: 'M22 12a10 10 0 1 1-20 0 10 10 0 1 1 20 0M12 7v6m0 4v.1',
  income: 'M18 6 6 18M6 8v10h10',
  expense: 'M6 18 18 6M8 6h10v10',
  category: 'M3 3h9l9 9-9 9-9-9V3Zm5 5h.01',
  list: 'M8 6h13M8 12h13M8 18h13M3 6h.5M3 12h.5M3 18h.5',
  receipt: 'M5 3v18l3-2 4 2 4-2 3 2V3l-3 2-4-2-4 2-3-2Zm4 6h6m-6 4h4',
  eye: 'M2 12Q12-4 22 12 12 28 2 12Zm13 0a3 3 0 1 1-6 0 3 3 0 0 1 6 0',
  hidden: 'M3 3l18 18M9 5.5Q16 3 22 12l-3 4M5 8l-3 4q6 9 14 6M10 10a3 3 0 0 0 4 4',
};

@Component({
  standalone: true,
  selector: 'app-icon',
  templateUrl: './icon.component.html',
  styleUrl: './icon.component.scss',
})
export class IconComponent {
  readonly name = input.required<keyof typeof paths>();
  protected readonly paths = paths;
}