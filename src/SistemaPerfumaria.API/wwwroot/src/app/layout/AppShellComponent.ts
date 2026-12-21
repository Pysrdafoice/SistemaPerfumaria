import { Component, inject, OnInit } from '@angular/core';
import {
  Router,
  RouterOutlet,
} from '@angular/router';
import { AuthService } from '../core/auth/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss',
})
export class AppShellComponent implements OnInit {
  readonly autenticacao = inject(AuthService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    const rota = this.router.url;
    if (!rota.startsWith('/painel/dashboard')) {
      this.autenticacao.permitirNavegacao('/painel/dashboard');
      void this.router.navigateByUrl('/painel/dashboard');
    }
  }

  sair(): void {
    this.autenticacao.sair();
    void this.router.navigateByUrl('/');
  }
}
