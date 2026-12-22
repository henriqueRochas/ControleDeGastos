import { Component, OnInit, inject, signal } from '@angular/core';
import { DespesaService } from '../../services/despesa.service';
import { CategoriaService } from '../../services/categoria.service';
import { Despesa, CriarDespesa } from '../../models/despesa.model';
import { Categoria } from '../../models/categoria.model';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-despesas',
  imports: [CurrencyPipe, DatePipe, FormsModule],
  templateUrl: './despesas.html',
  styleUrl: './despesas.css',
})
export class Despesas implements OnInit {
  private despesaService = inject(DespesaService);
  private categoriaService = inject(CategoriaService);

  despesas = signal<Despesa[]>([]);
  totalItens = signal<number>(0);
  paginaAtual = signal<number>(1);
  totalPaginas = signal<number>(1);
  categorias = signal<Categoria[]>([]);
  mensagemErro = signal<string>('');
  mensagemSucesso = signal<string>('');
  idEmEdicao = signal<number | null>(null); // O | É EQUIVALENTE AO NULLABLE(?) DO C#
  resumoDespesa = signal<number | null>(null);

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
    this.carregarCategorias();
  }

  carregarDespesas(): void {
    this.despesaService.listar(this.paginaAtual(), 5, this.categoriaFiltro, this.mesFiltro, this.anoFiltro, this.descricaoFiltro).subscribe({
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

  carregarCategorias(): void {
    this.categoriaService.listar().subscribe({
      next: (resposta) => {
        this.categorias.set(resposta);
      },
      error: (erro) => {
        console.error('Erro ao carregar categorias', erro);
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
            categoriaId: 0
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

  iniciarEdicao(despesa: Despesa): void {
    this.mensagemSucesso.set('');
    this.mensagemErro.set('');
    this.idEmEdicao.set(despesa.id);

    this.novaDespesa = {
      descricao: despesa.descricao,
      valor: despesa.valor,
      data: despesa.data.substring(0, 10),
      categoriaId: despesa.categoriaId
    };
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

  resumo(ano?: number, mes?: number): void {
    this.despesaService.resumo().subscribe({
      next: (resposta) => {
        this.carregarDespesas();
        this.resumoDespesa.set(this.anoFiltro);
        this.resumoDespesa.set(this.mesFiltro);
      }
    })
  }
}

