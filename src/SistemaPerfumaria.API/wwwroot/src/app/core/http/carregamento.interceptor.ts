import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';

import { CarregamentoService } from '../carregamento/carregamento.service';

/** Conta as chamadas em andamento para a barra de carregamento do topo. */
export const carregamentoInterceptor: HttpInterceptorFn = (requisicao, proximo) => {
  const carregamento = inject(CarregamentoService);
  carregamento.iniciarRequisicao();
  return proximo(requisicao).pipe(finalize(() => carregamento.finalizarRequisicao()));
};
