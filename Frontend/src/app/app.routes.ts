import { Routes } from '@angular/router';
import { CategoryCadastroComponent } from './modules/pages/category/cadastro/category-cadastro.component';
import { CategoryListagemComponent } from './modules/pages/category/listagem/category-listagem.component';
import { TransactionCadastroComponent } from './modules/pages/transaction/cadastro/transaction-cadastro.component';
import { TransactionListagemComponent } from './modules/pages/transaction/listagem/transaction-listagem.component';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: TransactionListagemComponent,
    title: 'Transações | Digital Wallet',
  },
  {
    path: 'incluir',
    component: TransactionCadastroComponent,
    data: { mode: 'incluir' },
    title: 'Nova transação | Digital Wallet',
  },
  {
    path: 'editar/:id',
    component: TransactionCadastroComponent,
    data: { mode: 'editar' },
    title: 'Editar transação | Digital Wallet',
  },
  {
    path: 'visualizar/:id',
    component: TransactionCadastroComponent,
    data: { mode: 'visualizar' },
    title: 'Visualizar transação | Digital Wallet',
  },
  {
    path: 'excluir/:id',
    component: TransactionCadastroComponent,
    data: { mode: 'excluir' },
    title: 'Excluir transação | Digital Wallet',
  },
  {
    path: 'imprimir/:id',
    component: TransactionCadastroComponent,
    data: { mode: 'imprimir' },
    title: 'Comprovante | Digital Wallet',
  },
  {
    path: 'categoria',
    children: [
      {
        path: '',
        component: CategoryListagemComponent,
        title: 'Categorias | Digital Wallet'
      },
      {
        path: 'incluir',
        component: CategoryCadastroComponent,
        data: { mode: 'incluir' },
        title: 'Nova categoria | Digital Wallet',
      },
      {
        path: 'editar/:id',
        component: CategoryCadastroComponent,
        data: { mode: 'editar' },
        title: 'Editar categoria | Digital Wallet',
      },
      {
        path: 'visualizar/:id',
        component: CategoryCadastroComponent,
        data: { mode: 'visualizar' },
        title: 'Visualizar categoria | Digital Wallet',
      },
      {
        path: 'excluir/:id',
        component: CategoryCadastroComponent,
        data: { mode: 'excluir' },
        title: 'Excluir categoria | Digital Wallet',
      },
    ],
  },
  {
    path: 'componentes',
    title: 'Componentes | Digital Wallet',
    loadComponent: () =>
      import('./modules/pages/components-demo/components-demo.component').then(
        (page) => page.ComponentsDemoComponent,
      ),
  },
  { path: '**', redirectTo: '' },
];