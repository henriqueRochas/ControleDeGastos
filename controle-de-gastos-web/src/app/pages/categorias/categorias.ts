import { Component, OnInit, inject, signal } from '@angular/core';
import { CategoriaService } from '../../services/categoria.service';
import { Categoria, CriarCategoria } from '../../models/categoria.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-categorias',
  imports: [FormsModule],
  templateUrl: './categorias.html',
  styleUrl: './categorias.css',
})

export class Categorias implements OnInit{
  private categoriaService = inject(CategoriaService);

  categorias = signal<Categoria[]>([]);
  mensagemSucesso = signal<string>('');
  mensagemErro = signal<string>('');
  idEmEdicao = signal<number | null>(null);

  novaCategoria: CriarCategoria = {
    nome: ''
  }

  ngOnInit(): void {
    this.carregarCategorias();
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

  salvarCategoria(): void {
    this.mensagemSucesso.set('');
    this.mensagemErro.set('');
    const id = this.idEmEdicao();

    if (id !== null) {
      this.categoriaService.atualizar(id, this.novaCategoria).subscribe({
        next: () => {
          this.cancelarEdicao();
          this.mensagemSucesso.set('Categoria atualizada com sucesso!');
          this.carregarCategorias();
        },
        error: (erro) => {
          this.mensagemErro.set('Categoria não atualizada!');
          console.error('Erro ao atualizar categoria!', erro)
        }
      });
    } else {
      this.categoriaService.criar(this.novaCategoria).subscribe({
        next: () => {
          this.novaCategoria = {
            nome: ''
          }

          this.mensagemSucesso.set('Categoria cadastrada com sucesso!');
          this.carregarCategorias();
        },
        error: (erro) => {
          this.mensagemErro.set('Não foi possível salvar. Verifique se preencheu todos os campos corretamente.')
          console.error('Erro ao salvar categoria', erro);
        }
      });
    }
  }

  iniciarEdicao(categoria: Categoria): void {
    this.mensagemSucesso.set('');
    this.mensagemErro.set('');
    this.idEmEdicao.set(categoria.id);

    this.novaCategoria = {
      nome: categoria.nome
    };
  }

  cancelarEdicao(): void {
    this.idEmEdicao.set(null);
    this.novaCategoria = {
      nome: ''
    }
  }

  deletarCategoria(id: number): void {
    this.categoriaService.deletar(id).subscribe({
      next: () => {
        this.mensagemSucesso.set('Categoria removida com sucesso!')
        this.carregarCategorias();
      },
      error: (erro) => {
        this.mensagemErro.set('Categoria não removida!');
        console.error('Erro ao deletar categoria', erro);
      }
    });
  }
}

