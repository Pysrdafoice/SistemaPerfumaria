import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';

import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { AcertoMarca, AcertoMensal, AcertoTotais } from '../../core/models/acerto.model';
import { SituacaoPedidoCompra } from '../../core/models/pedido-compra.model';
import { AcertosService } from '../../core/services/acertos.service';
import { dataBr, gerarExcelDoAcerto, nomeDoArquivo, nomeDoMes } from './acerto-excel';

@Component({
  selector: 'app-acerto',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './acerto.component.html',
  styleUrl: './acerto.component.scss',
})
export class AcertoComponent implements OnInit {
  private readonly servico = inject(AcertosService);

  readonly SituacaoPedidoCompra = SituacaoPedidoCompra;
  readonly dataBr = dataBr;

  private readonly agora = new Date();
  private readonly anoAtual = this.agora.getFullYear();
  private readonly mesAtual = this.agora.getMonth() + 1;

  readonly ano = signal(this.anoAtual);
  readonly mes = signal(this.mesAtual);
  readonly acerto = signal<AcertoMensal | null>(null);
  readonly marcaEscolhida = signal<number | null>(null);
  readonly carregando = signal(false);
  readonly baixando = signal(false);
  readonly erro = signal('');

  readonly anoAtualMes = `${this.anoAtual}-${String(this.mesAtual).padStart(2, '0')}`;

  readonly valorDoMes = computed(
    () => `${this.ano()}-${String(this.mes()).padStart(2, '0')}`,
  );
  readonly tituloDoMes = computed(() => nomeDoMes(this.ano(), this.mes()));
  readonly ehMesAtual = computed(
    () => this.ano() === this.anoAtual && this.mes() === this.mesAtual,
  );

  readonly marcaSelecionada = computed<AcertoMarca | null>(() => {
    const id = this.marcaEscolhida();
    const dados = this.acerto();
    if (!dados || id === null) return null;
    return dados.marcas.find((m) => (m.marcaId ?? 0) === id) ?? null;
  });

  readonly visao = computed<AcertoTotais | null>(
    () => this.marcaSelecionada() ?? this.acerto()?.totais ?? null,
  );

  readonly nomeDaVisao = computed(() => this.marcaSelecionada()?.marca ?? 'Todas as marcas');

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set('');

    this.servico.mensal(this.ano(), this.mes()).subscribe({
      next: (dados) => {
        this.acerto.set(dados);
        if (this.marcaEscolhida() !== null && !dados.marcas.some((m) => (m.marcaId ?? 0) === this.marcaEscolhida())) {
          this.marcaEscolhida.set(null);
        }
        this.carregando.set(false);
      },
      error: (erro: HttpErrorResponse) => {
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível carregar o acerto do mês.'));
        this.carregando.set(false);
      },
    });
  }

  aoMudarMes(valor: string): void {
    const [ano, mes] = valor.split('-').map(Number);
    if (!ano || !mes) return;
    this.irPara(ano, mes);
  }

  mover(delta: number): void {
    const indice = this.ano() * 12 + (this.mes() - 1) + delta;
    this.irPara(Math.floor(indice / 12), (indice % 12) + 1);
  }

  private irPara(ano: number, mes: number): void {
    if (ano * 12 + mes > this.anoAtual * 12 + this.mesAtual) return;
    this.ano.set(ano);
    this.mes.set(mes);
    this.carregar();
  }

  escolherMarca(marcaId: number | null): void {
    this.marcaEscolhida.set(marcaId);
  }

  idDaMarca(marca: AcertoMarca): number {
    return marca.marcaId ?? 0;
  }

  situacaoDoBoleto(situacao: SituacaoPedidoCompra, emAtraso: boolean): 'paid' | 'late' | 'pending' {
    if (situacao === SituacaoPedidoCompra.Pago) return 'paid';
    return emAtraso ? 'late' : 'pending';
  }

  textoDoBoleto(situacao: SituacaoPedidoCompra, emAtraso: boolean): string {
    if (situacao === SituacaoPedidoCompra.Pago) return 'Pago';
    return emAtraso ? 'Atrasado' : 'A pagar';
  }

  imprimir(): void {
    window.print();
  }

  async baixarExcel(): Promise<void> {
    const dados = this.acerto();
    if (!dados || this.baixando()) return;

    this.baixando.set(true);
    this.erro.set('');

    try {
      const arquivo = await gerarExcelDoAcerto(dados);
      const endereco = URL.createObjectURL(arquivo);
      const link = document.createElement('a');
      link.href = endereco;
      link.download = nomeDoArquivo(dados.ano, dados.mes);
      document.body.appendChild(link);
      link.click();
      link.remove();
      setTimeout(() => URL.revokeObjectURL(endereco), 1000);
    } catch {
      this.erro.set('Não foi possível gerar o arquivo Excel. Tente de novo.');
    } finally {
      this.baixando.set(false);
    }
  }
}
