import { Routes } from '@angular/router';
import { Despesas } from './pages/despesas/despesas'

export const routes: Routes = [
  { path: '', redirectTo: 'despesas', pathMatch: 'full' },
  { path: 'despesas', component: Despesas }

];
