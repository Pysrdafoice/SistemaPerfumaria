import { Component, inject, OnInit } from '@angular/core';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet,
} from '@angular/router';
import { AuthService } from '../core/auth/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss',
})
export class AppShellComponent implements OnInit {
  readonly autenticacao = inject(AuthService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    const rota = this.router.url;
    if (rota && rota !== '/painel') {
      this.autenticacao.permitirNavegacao(rota);
    } else {
      this.autenticacao.permitirNavegacao('/painel/dashboard');
      void this.router.navigateByUrl('/painel/dashboard');
    }
  }

  permitirNavegacao(rota: string): void {
    this.autenticacao.permitirNavegacao(rota);
  }

  sair(): void {
    this.autenticacao.sair();
    void this.router.navigateByUrl('/');
  }
}
