import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DespesasPaginadas } from '../models/despesa.model';

@Injectable({
  providedIn: 'root'
})
export class DespesaService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5011/api/Despesas';

  listar(): Observable<DespesasPaginadas> {
    return this.http.get<DespesasPaginadas>(this.apiUrl);
  }
}
