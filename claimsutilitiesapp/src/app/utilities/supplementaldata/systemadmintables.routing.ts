import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { SupplementaldataComponent } from './supplementaldata.component';
import { SupplementalfielddataSectionComponent } from './supplementalfielddata-section/supplementalfielddata-section.component';
import { IndexesComponent } from './supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementalfielddata-section/admintables/admintables.component';
import { FieldsComponent } from './supplementalfielddata-section/fields/fields.component';

const routes: Routes = [
  {
    path: '', component: SupplementaldataComponent,
    data: { title: 'sadministrative', tabletype: '8' }
  },
  {
    path: 'systemadmintables/indexes', component: IndexesComponent,
    data: { title: 'systemadmintablesindex', pagetitle: 'systemadmintables', tabletype: '8' }
  },
  {
    path: 'systemadmintables/fields', component: FieldsComponent,
    data: { title: 'systemadmintablesfield', pagetitle: 'systemadmintables', tabletype: '8' }
  }
];

export const SystemAdminRoutes = RouterModule.forChild(routes);
