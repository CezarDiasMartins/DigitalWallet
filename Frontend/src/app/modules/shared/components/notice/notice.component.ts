import { Component, input, output } from '@angular/core';
import { IconComponent } from '../icon/icon.component';

@Component({
  standalone: true,
  selector: 'app-notice',
  imports: [IconComponent],
  templateUrl: './notice.component.html',
  styleUrl: './notice.component.scss',
})
export class NoticeComponent {
  readonly type = input<'success' | 'error' | 'warning'>('error');
  readonly retryable = input(false);
  readonly retry = output<void>();
}