import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { CodeRelationshipComponent } from './coderelationship.component';

const routes: Routes = [
  {
    path: '', component: CodeRelationshipComponent, data: { title: 'coderelationshipparm' }
  }
];

export const CodeRelationshipRoutes = RouterModule.forChild(routes);
