import { Routes } from '@angular/router';

import {
  authGuard,
  landingGuard,
  visitanteGuard,
} from './core/auth/auth.guard';
import { AppShellComponent } from './layout/AppShellComponent';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    canActivate: [landingGuard],
    loadComponent: () =>
      import('./pages/landing-page/app').then((module) => module.App),
  },
  {
    path: 'login',
    canActivate: [visitanteGuard],
    loadComponent: () =>
      import('./pages/login/login.component').then(
        (module) => module.LoginComponent,
      ),
  },
  {
    path: 'painel',
    component: AppShellComponent,
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./pages/dashboard/dashboard.component').then(
            (module) => module.DashboardComponent,
          ),
      },
      {
        path: 'clientes',
        loadComponent: () =>
          import('./pages/clientes/clientes.component').then(
            (module) => module.ClientesComponent,
          ),
      },
      {
        path: 'produtos',
        loadComponent: () =>
          import('./pages/produtos/produtos.component').then(
            (module) => module.ProdutosComponent,
          ),
      },
      {
        path: 'catalogos',
        loadComponent: () =>
          import('./pages/catalogos/catalogos.component').then(
            (module) => module.CatalogosComponent,
          ),
      },
      {
        path: 'estoque',
        loadComponent: () =>
          import('./pages/estoque/estoque.component').then(
            (module) => module.EstoqueComponent,
          ),
      },
      {
        path: 'vendas',
        loadComponent: () =>
          import('./pages/vendas/vendas.component').then(
            (module) => module.VendasComponent,
          ),
      },
      {
        path: 'recebimentos',
        loadComponent: () =>
          import('./pages/recebimentos/recebimentos.component').then(
            (module) => module.RecebimentosComponent,
          ),
      },
      {
        path: 'despesas',
        loadComponent: () =>
          import('./pages/despesas/despesas.component').then(
            (module) => module.DespesasComponent,
          ),
      },
      {
        path: 'notas',
        loadComponent: () =>
          import('./pages/notas/notas.component').then(
            (module) => module.NotasComponent,
          ),
      },
      {
        path: 'configuracoes',
        loadComponent: () =>
          import('./pages/configuracoes/configuracoes.component').then(
            (module) => module.ConfiguracoesComponent,
          ),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
