import { Routes, RouterModule } from '@angular/router';
import { ClaimsactivitylogComponent } from './claimsactivitylog/claimsactivitylog.component';

const routes: Routes = [
  {
    path: '', component: ClaimsactivitylogComponent, data: { title: 'claimsactivitylogsetupparm' }
  }
];

export const ClaimsActivityLogSetupRoutes = RouterModule.forChild(routes);

