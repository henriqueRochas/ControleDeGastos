import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Categoria } from '../models/categoria.model';

@Injectable({ //FAZ COM QUE NÃO SEJA NECESSARIO INSERIR A INJEÇÃO NO APPCONFIG E AUTOMATICAMENTE DIZ QUE A CLASSE PODE SER COMPATILHADA COM OUTRAS CLASSES
  providedIn: 'root'
})
export class CategoriaService {
  private http = inject(HttpClient); // INJEÇÃO DE DEPENDENCIA DO ANGULAR
  private apiUrl = 'http://localhost:5011/api/Categorias';

  listar(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(this.apiUrl); 
    }
  }

