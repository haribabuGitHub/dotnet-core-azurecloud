import { Routes, RouterModule } from '@angular/router';
import { WorkersCompTransComponent } from './workerscomptrans.component';


const routes: Routes = [
  {
    path: '', component: WorkersCompTransComponent, data: { title: 'workerscomptransmapping' }
  }
];

export const WorkersCompTransRoutes = RouterModule.forChild(routes);