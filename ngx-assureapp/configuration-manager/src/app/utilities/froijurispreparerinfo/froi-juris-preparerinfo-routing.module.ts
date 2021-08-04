import { Routes, RouterModule } from '@angular/router';
import { FroiJurisPreparerinfoComponent } from './froi-juris-preparerinfo.component';

const routes: Routes = [
  {
    path: '', redirectTo: 'froi', pathMatch: 'full'
  },
  {
    path: 'froi', component: FroiJurisPreparerinfoComponent, data: { title: 'froipreparerinfoparm', formName: "froi" }
  },
  {
    path: 'juris', component: FroiJurisPreparerinfoComponent, data: { title: 'jurispreparerinfoparm', formName: "juris" }
  }
];

export const FroiJurisPreparerinfoRoutes = RouterModule.forChild(routes);