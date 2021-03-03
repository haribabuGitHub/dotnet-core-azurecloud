import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  {
    path: '', component: SupplementaldataComponent,
    data: { title: 'supplementaldata', tabletype: '6' }
  },
  {
    path: 'supplementaldata/indexes', component: IndexesComponent,
    data: { title: 'supplementalindex', pagetitle: 'supplementaltables', tabletype: '6' }
  },
  {
    path: 'supplementaldata/fields', component: FieldsComponent,
    data: { title: 'supplementalfield', pagetitle: 'supplementaltables', tabletype: '6' }
  },

];

export const ScriptEditorRoutes = RouterModule.forChild(routes);
