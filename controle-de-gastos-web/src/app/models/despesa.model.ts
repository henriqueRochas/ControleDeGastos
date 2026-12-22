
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
  totalGeral: number;
  quantidadeDespesas: number;
  porCategoria: ResumoCategoria[];
  };

export interface ResumoCategoria {
  categoriaid: number;
  categoriaNome: string;
  total: number;
  quantidadeDespesas: number;
};
