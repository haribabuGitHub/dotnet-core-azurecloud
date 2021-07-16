import { FieldsComponent } from './supplementalfielddata-section/fields/fields.component';
import { IndexesComponent } from './supplementalfielddata-section/indexes/indexes.component';
import { SupplementaldataComponent } from './supplementaldata.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  {
    path: '', component: SupplementaldataComponent,
    data: { title: 'supplementaldata', tabletype: '6' }
  },
  {
    path: 'indexes', component: IndexesComponent,
    data: { title: 'supplementalindex', pagetitle: 'supplementaltables', tabletype: '6' }
  },
  {
    path: 'fields', component: FieldsComponent,
    data: { title: 'supplementalfield', pagetitle: 'supplementaltables', tabletype: '6' }
  },

];

export const supplementalRoutes = RouterModule.forChild(routes);
