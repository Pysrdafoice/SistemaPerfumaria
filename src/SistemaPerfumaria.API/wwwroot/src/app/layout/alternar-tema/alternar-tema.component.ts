import { Component, inject } from '@angular/core';

import { TemaService } from '../../core/tema/tema.service';

@Component({
  selector: 'app-alternar-tema',
  standalone: true,
  templateUrl: './alternar-tema.component.html',
  styleUrl: './alternar-tema.component.scss',
})
export class AlternarTemaComponent {
  readonly tema = inject(TemaService);
}
