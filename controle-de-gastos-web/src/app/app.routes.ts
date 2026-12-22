import { Routes } from '@angular/router';
import { Despesas } from './pages/despesas/despesas'
import { Categorias } from './pages/categorias/categorias';
import { Resumo } from './pages/resumo/resumo';

export const routes: Routes = [
  { path: '', redirectTo: 'despesas', pathMatch: 'full' },
  { path: 'despesas', component: Despesas },
  { path: 'categorias', component: Categorias },
  { path: 'resumo', component: Resumo }
];
