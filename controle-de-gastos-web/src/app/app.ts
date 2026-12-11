import { Component, OnInit, inject, signal } from '@angular/core';
import { DespesaService } from './services/despesa.service'; 
import { Despesa } from './models/despesa.model';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private despesaService = inject(DespesaService);

  despesas = signal<Despesa[]>([]);
  totalItens = signal<number>(0);

  ngOnInit(): void {
    this.despesaService.listar().subscribe({
      next: (resposta) => {
        this.despesas.set(resposta.itens);
        this.totalItens.set(resposta.totalItens);
      },
      error: (erro) => {
        console.error('Erro ao buscar despesas:', erro);
      }
    });
  }
}
