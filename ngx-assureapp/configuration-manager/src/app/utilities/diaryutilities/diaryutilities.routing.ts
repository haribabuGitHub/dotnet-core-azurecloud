import { DiaryutilitiesComponent } from './diaryutilities.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  {
    path: '', component: DiaryutilitiesComponent, data: { title: 'diaryutilities' },
  },
  
];

export const DiaryUtilitiesRoutes = RouterModule.forChild(routes);
