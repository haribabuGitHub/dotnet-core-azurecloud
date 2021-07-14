import { ScriptEditorComponent } from './script-editor.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { EditorComponent } from './editor/editor.component';

const routes: Routes = [
  {
    path: '', component: ScriptEditorComponent, data: { title: 'paymentsetupparm' },
  },
  {
    path: 'script/:scriptid', component: EditorComponent,
  },
];

export const ScriptEditorRoutes = RouterModule.forChild(routes);
