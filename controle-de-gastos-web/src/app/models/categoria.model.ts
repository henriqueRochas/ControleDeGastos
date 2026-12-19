export interface Categoria {
  id: number;
  nome: string;
}

export interface CriarCategoria {
  nome: string;
}

export interface ResumoCategoria {
  total: number;
  quantidadeDespesas: number;
}
