import { Routes, RouterModule } from '@angular/router';
import {CheckstubtextComponent} from './checkstubtext.component';


const routes: Routes = [
  {
    path: '', component: CheckstubtextComponent, data: { title: 'checkstubtextsetupparm' }
  }
];

export const CheckStubTextSetupRoutes = RouterModule.forChild(routes);