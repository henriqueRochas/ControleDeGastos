import { Component,inject, OnInit, signal } from '@angular/core';
import { DespesaService } from '../../services/despesa.service';
import { Despesa, CriarDespesa } from '../../models/despesa.model';

@Component({
  selector: 'app-despesas',
  imports: [],
  templateUrl: './despesas.html',
  styleUrl: './despesas.css',
})
export class Despesas implements OnInit {
  private despesaService = inject(DespesaService);
  despesas = signal<Despesa[]>([]);
  totalItens = signal<number>(0);
  paginaAtual = signal<number>(1);
  totalPaginas = signal<number>(1);
  mensagemErro = signal<string>('');
  mensagemSucesso = signal<string>('');
  idEmEdicao = signal<number | null>(null); // O | É EQUIVALENTE AO NULLABLE(?) DO C#

  novaDespesa: CriarDespesa = {
    descricao: '',
    valor: 0,
    data: '',
    categoriaId: 0
  }

  categoriaFiltro: number | null = null;
  mesFiltro: number | null = null;
  anoFiltro: number | null = null;
  descricaoFiltro: string = '';
  ngOnInit(): void {
    this.carregarDespesas();
  }

  carregarDespesas(): void {
    this.despesaService.listar(this.paginaAtual(), 5, this.categoriaFiltro, this.mesFiltro, this.anoFiltro, this.descricaoFiltro).subscribe({
      next: (resposta) => {
        this.despesas.set(resposta.itens);
        this.totalItens.set(resposta.totalItens);
      },
      error: (erro) => {
        console.error('Erro ao buscar despesas: ', erro);
      }
    });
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

  salvarDespesa(): void {
    this.mensagemErro.set('');
    this.mensagemSucesso.set('');
    const id = this.idEmEdicao();

    if (id !== null) {
      this.despesaService.atualizar(id, this.novaDespesa).subscribe({
        next: () => {
          this.cancelarEdicao();
          this.mensagemSucesso.set('Despesa atualizada com sucesso!')
          this.carregarDespesas();
        },
        error: (erro) => {
          this.mensagemErro.set('Despesa não atualizada!');
          console.error('Erro ao atualizar despesa!', erro)
        }
      });
    } else {
      this.despesaService.criar(this.novaDespesa).subscribe({
        next: () => {
          this.novaDespesa = {
            descricao: '',
            valor: 0,
            data: '',
            categoriaId: 0,
          }

          this.mensagemSucesso.set('Despesa cadastrada com sucesso!');

          this.carregarDespesas();
        },
        error: (erro) => {
          this.mensagemErro.set('Não foi possível salvar. Verifique se preencheu todos os campos corretamente.')
          console.error('Erro ao salvar despesas', erro);
        }
      });
    }
  }

  cancelarEdicao(): void {
    this.idEmEdicao.set(null);
    this.novaDespesa = {
      descricao: '',
      valor: 0,
      data: '',
      categoriaId: 0
    }
  }
  filtrar(): void {
    this.paginaAtual.set(1);
    this.carregarDespesas();
  }

  limparFiltros(): void {
    this.categoriaFiltro = null;
    this.mesFiltro = null;
    this.anoFiltro = null;
    this.descricaoFiltro = '';
    this.paginaAtual.set(1);
    this.carregarDespesas();
  }
}

