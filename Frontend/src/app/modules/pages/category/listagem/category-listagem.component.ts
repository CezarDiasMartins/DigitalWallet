import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../../../shared/components/icon/icon.component';
import { NoticeComponent } from '../../../shared/components/notice/notice.component';
import { PaginationComponent } from '../../../shared/components/pagination/pagination.component';
import { injectListagem } from '../../../shared/listagem';
import { errorMessage, WalletApiService } from '../../../shared/services/wallet-api.service';
import { date } from '../../../shared/wallet';

@Component({
  standalone: true,
  selector: 'app-category-listagem',
  imports: [RouterLink, IconComponent, NoticeComponent, PaginationComponent],
  templateUrl: './category-listagem.component.html',
  styleUrl: './category-listagem.component.scss',
})
export class CategoryListagemComponent {
  private readonly api = inject(WalletApiService);
  protected readonly list = injectListagem((page, size) => this.api.listCategories(page, size));
  protected readonly actions = [
    { path: '/categoria/visualizar', label: 'Visualizar', icon: 'eye' },
    { path: '/categoria/editar', label: 'Editar', icon: 'edit' },
    { path: '/categoria/excluir', label: 'Excluir', icon: 'delete' },
  ] as const;
  protected readonly date = date;
  protected readonly errorMessage = errorMessage;
}