import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DespesaService } from '../../services/despesa.service';
import { Despesas } from '../despesas/despesas';
import { ResumoDespesas } from '../../models/despesa.model';

@Component({
  selector: 'app-resumo',
  imports: [],
  templateUrl: './resumo.html',
  styleUrl: './resumo.css',
})


export class Resumo implements OnInit{
  private despesaService = inject(DespesaService);
  private despesa = inject(Despesas);

  resumoDespesa = signal<ResumoDespesas | null>(null);

  ngOnInit(): void {
    this.resumo();

  }

  resumo(): void {
    this.despesaService.resumo().subscribe({
      next: (resposta) => {
        this.despesa.carregarDespesas();
        this.resumoDespesa.set(resposta);
      }
    })
  }
}
