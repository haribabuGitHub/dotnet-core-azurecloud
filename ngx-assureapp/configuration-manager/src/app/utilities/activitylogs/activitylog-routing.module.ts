import { Routes, RouterModule } from '@angular/router';
import { ActivityLogComponent } from './activitylogs/activitylog.component';

const routes: Routes = [
  {
    path: '', component: ActivityLogComponent, data: { title: 'activitylogsetupparm' }
  }
];

export const ActivityLogSetupRoutes = RouterModule.forChild(routes);

