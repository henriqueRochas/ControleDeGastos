import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Despesa, DespesasPaginadas, CriarDespesa, ResumoDespesas } from '../models/despesa.model';

@Injectable({ //FAZ COM QUE NÃO SEJA NECESSARIO INSERIR A INJEÇÃO NO APPCONFIG E AUTOMATICAMENTE DIZ QUE A CLASSE PODE SER COMPATILHADA COM OUTRAS CLASSES
  providedIn: 'root'
})
export class DespesaService {
  private http = inject(HttpClient); // INJEÇÃO DE DEPENDENCIA DO ANGULAR
  private apiUrl = 'http://localhost:5011/api/Despesas';

  // OBSERVABLE BASICAMENTE SÓ DEVOLVE O PEDIDO "MONTADO" COMO SE SÓ PREPARASSE
  listar(pagina: number, tamanhoPagina: number, categoriaId: number | null = null, mes: number | null = null, ano: number | null = null, descricao: string): Observable<DespesasPaginadas> {
    let url = `${this.apiUrl}?pagina=${pagina}&tamanhoPagina=${tamanhoPagina}`;

    if (categoriaId !== null) {
      url += `&categoriaId=${categoriaId}`;
    }

    if (mes !== null) {
      url += `&mes=${mes}`;
    }

    if (ano !== null) {
      url += `&ano=${ano}`;
    }

    if (descricao.trim() !== '') {
      url += `&descricao=${descricao}`;
    }

    return this.http.get<DespesasPaginadas>(url);
  }

  deletar(id: number): Observable<void> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.delete<void>(url);
  }

  criar(novaDespesa: CriarDespesa): Observable<Despesa> {
    return this.http.post<Despesa>(this.apiUrl, novaDespesa);
  }

  atualizar(id: number, despesa: CriarDespesa): Observable<void> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.put<void>(url, despesa);
  }

  resumo(mes: number | null = null, ano: number | null = null): Observable<ResumoDespesas> {
    let url = `${this.apiUrl}/resumo`;

    if (ano !== null) {
      url += `?ano=${ano}`;
    }

    if (mes !== null) {
      url += `?mes=${mes}`;
    }

    return this.http.get<ResumoDespesas>(url);
  }
}
