import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DespesaService } from '../../services/despesa.service';
import { ResumoDespesas } from '../../models/despesa.model';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-resumo',
  imports: [FormsModule, CurrencyPipe],
  templateUrl: './resumo.html',
  styleUrl: './resumo.css',
})


export class Resumo implements OnInit{
  private despesaService = inject(DespesaService);

  resumoDespesa = signal<ResumoDespesas | null>(null);

  mesFiltro: number | null = null;
  anoFiltro: number | null = null;

  ngOnInit(): void {
    this.carregarResumo();

  }

  carregarResumo(): void {
    this.despesaService.resumo(this.mesFiltro, this.anoFiltro).subscribe({
      next: (resposta) => {
        this.resumoDespesa.set(resposta);
      },
      error: (erro) => {
        console.error('Erro ao carregar resumo: ', erro);
      }
    })
  }

  filtrar(): void {
    this.carregarResumo();
  }

  limparFiltros(): void {
    this.mesFiltro = null;
    this.anoFiltro = null;
    this.carregarResumo();
  }
}
