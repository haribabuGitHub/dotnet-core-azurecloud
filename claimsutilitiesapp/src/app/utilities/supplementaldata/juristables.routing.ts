import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { SupplementaldataComponent } from './supplementaldata.component';
import { SupplementalfielddataSectionComponent } from './supplementalfielddata-section/supplementalfielddata-section.component';
import { IndexesComponent } from './supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementalfielddata-section/admintables/admintables.component';
import { FieldsComponent } from './supplementalfielddata-section/fields/fields.component';

const routes: Routes = [
  {
    path: '', component: SupplementaldataComponent,
    data: { title: 'jurisdictional', tabletype: '9' }
  },
  {
    path: 'juristables/indexes', component: IndexesComponent,
    data: { title: 'juristablesindex', pagetitle: 'juristables', tabletype: '9' }
  },
  {
    path: 'juristables/fields', component: FieldsComponent,
    data: { title: 'juristablesfield', pagetitle: 'juristables', tabletype: '9' }
  },
];

export const ScriptEditorRoutes = RouterModule.forChild(routes);
