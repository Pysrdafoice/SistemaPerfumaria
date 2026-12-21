import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';
import { AlternarTemaComponent } from './alternar-tema/alternar-tema.component';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, AlternarTemaComponent],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss',
})
export class AppShellComponent {
  readonly autenticacao = inject(AuthService);
  private readonly router = inject(Router);

  sair(): void {
    this.autenticacao.sair();
    void this.router.navigateByUrl('/');
  }
}
