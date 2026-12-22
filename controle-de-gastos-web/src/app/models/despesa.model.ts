import { Categoria } from "./categoria.model";

export interface Despesa {
  id: number;
  descricao: string;
  valor: number;
  data: string;
  categoriaId: number;
  categoriaNome: string;
}

export interface DespesasPaginadas {
  paginaAtual: number;
  tamanhoPagina: number;
  totalItens: number;
  totalPaginas: number;
  itens: Despesa[];
}

export interface CriarDespesa {
  descricao: string;
  valor: number;
  data: string;
  categoriaId: number;
}

export interface ResumoDespesas {
  total: number;
  quantidadeDespesas: number;
  categoria: Categoria[];
}
