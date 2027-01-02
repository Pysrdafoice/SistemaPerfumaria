import { Routes } from '@angular/router';

import { authGuard, visitanteGuard } from './core/auth/auth.guard';
import { AppShellComponent } from './layout/AppShellComponent';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    canActivate: [visitanteGuard],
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
    path: 'recuperar-senha',
    canActivate: [visitanteGuard],
    loadComponent: () =>
      import('./pages/recuperar-senha/recuperar-senha.component').then(
        (module) => module.RecuperarSenhaComponent,
      ),
  },
  {
    path: 'verifique-seu-email',
    canActivate: [visitanteGuard],
    loadComponent: () =>
      import('./pages/confirmacao-email/verifique-email.component').then(
        (module) => module.VerifiqueEmailComponent,
      ),
  },
  {
    // Sem guarda: o link do e-mail precisa abrir mesmo com outra conta conectada no navegador.
    path: 'confirmar-email',
    loadComponent: () =>
      import('./pages/confirmacao-email/confirmar-email.component').then(
        (module) => module.ConfirmarEmailComponent,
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
        path: 'compras',
        loadComponent: () =>
          import('./pages/compras/compras.component').then(
            (module) => module.ComprasComponent,
          ),
      },
      {
        path: 'acerto',
        loadComponent: () =>
          import('./pages/acerto/acerto.component').then(
            (module) => module.AcertoComponent,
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
        path: 'notificacoes',
        loadComponent: () =>
          import('./pages/notificacoes/notificacoes-page.component').then(
            (module) => module.NotificacoesPageComponent,
          ),
      },
      {
        path: 'tutorial',
        loadComponent: () =>
          import('./pages/tutorial/tutorial.component').then(
            (module) => module.TutorialComponent,
          ),
      },
      {
        path: 'configuracoes',
        loadComponent: () =>
          import('./pages/configuracoes/configuracoes.component').then(
            (module) => module.ConfiguracoesComponent,
          ),
      },
      {
        path: 'configuracoes/notificacoes',
        loadComponent: () =>
          import('./pages/configuracoes/configuracoes-notificacoes.component').then(
            (module) => module.ConfiguracoesNotificacoesComponent,
          ),
      },
    ],
  },
  // Atalhos: as telas ficam dentro do painel, com o mesmo cabeçalho, menu e proteção de login.
  { path: 'notificacoes', pathMatch: 'full', redirectTo: 'painel/notificacoes' },
  {
    path: 'configuracoes/notificacoes',
    pathMatch: 'full',
    redirectTo: 'painel/configuracoes/notificacoes',
  },
  { path: '**', redirectTo: '' },
];
