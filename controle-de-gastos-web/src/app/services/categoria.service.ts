import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Categoria, CriarCategoria } from '../models/categoria.model';

@Injectable({ //FAZ COM QUE NÃO SEJA NECESSARIO INSERIR A INJEÇÃO NO APPCONFIG E AUTOMATICAMENTE DIZ QUE A CLASSE PODE SER COMPATILHADA COM OUTRAS CLASSES
  providedIn: 'root'
})
export class CategoriaService {
  private http = inject(HttpClient); // INJEÇÃO DE DEPENDENCIA DO ANGULAR
  private apiUrl = 'http://localhost:5011/api/Categorias';

  listar(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(this.apiUrl);
  }

  criar(novaCategoria: CriarCategoria): Observable<Categoria> {
    return this.http.post<Categoria>(this.apiUrl, novaCategoria);
  }

  deletar(id: number): Observable<void> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.delete<void>(url);
  }

  atualizar(id: number, categoria: CriarCategoria): Observable<void> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.put<void>(url, categoria);
  }
}

