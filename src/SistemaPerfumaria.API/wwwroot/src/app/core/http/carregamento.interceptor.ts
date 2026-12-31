import { HttpContextToken, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';

import { CarregamentoService } from '../carregamento/carregamento.service';

/** Marca chamadas que não devem mexer na barra do topo, como as fotos das listas. */
export const SEM_BARRA_DE_CARREGAMENTO = new HttpContextToken<boolean>(() => false);

/** Conta as chamadas em andamento para a barra de carregamento do topo. */
export const carregamentoInterceptor: HttpInterceptorFn = (requisicao, proximo) => {
  if (requisicao.context.get(SEM_BARRA_DE_CARREGAMENTO)) return proximo(requisicao);

  const carregamento = inject(CarregamentoService);
  carregamento.iniciarRequisicao();
  return proximo(requisicao).pipe(finalize(() => carregamento.finalizarRequisicao()));
};
