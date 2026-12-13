import { Component, OnInit, inject, signal } from '@angular/core';
import { DespesaService } from './services/despesa.service'; 
import { Despesa } from './models/despesa.model';
import { CurrencyPipe, DatePipe } from '@angular/common';

@Component({
  selector: 'app-root',
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private despesaService = inject(DespesaService);

  despesas = signal<Despesa[]>([]);
  totalItenss = signal<number>(0);
  paginaAtual = signal<number>(1);
  totalPaginas = signal<number>(1);

  ngOnInit(): void {
    this.carregarDespesas();
  }

  carregarDespesas(): void {
    this.despesaService.listar(this.paginaAtual(), 5).subscribe({
      next: (resposta) => {
        this.despesas.set(resposta.itens);
        this.totalItens.set(resposta.totalItens);
        this.totalPaginas.set(resposta.totalPaginas);
      },
      error: (erro) => {
        console.error('Erro ao buscar despesas: ', erro);
      }
    });
  }

  paginaAnterior(): void {
    if (this.paginaAtual() > 1) {
      this.paginaAtual.set(this.paginaAtual() - 1);
      this.carregarDespesas();
    }
  }

  proximaPagina(): void {
    if (this.paginaAtual() < this.totalPaginas()) {
      this.paginaAtual.set(this.paginaAtual() + 1);
      this.carregarDespesas();
    }
  }

  deletarDespesa(id: number): void {
    this.despesaService.deletar(id).subscribe({
      next: () => {
        this.carregarDespesas();
      },
      error: (erro) => {
        console.error('Erro ao deletar despesas', erro);
      }
    });
  }
}
