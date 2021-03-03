import { AdmintablesComponent } from './supplementalfielddata-section/admintables/admintables.component';
import { FieldsComponent } from './supplementalfielddata-section/fields/fields.component';
import { IndexesComponent } from './supplementalfielddata-section/indexes/indexes.component';
import { SupplementaldataComponent } from './supplementaldata.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  {
    path: '', component: SupplementaldataComponent,
    data: { title: 'administrative', tabletype: '8' }
  },
  {
    path: 'admintables/indexes', component: IndexesComponent,
    data: { title: 'admintablesindex', pagetitle: 'admintables', tabletype: '8' }
  },
  {
    path: 'admintables/addtable', component: AdmintablesComponent,
    data: { title: 'addadmintables', pagetitle: 'admintables', tabletype: '8' }
  },
  {
    path: 'admintables/fields', component: FieldsComponent,
    data: { title: 'admintablesfield', pagetitle: 'admintables', tabletype: '8' }
  },
];

export const AdminTablesRoutes = RouterModule.forChild(routes);
