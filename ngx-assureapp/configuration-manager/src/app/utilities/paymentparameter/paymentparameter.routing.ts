import { PaymentparameterComponent } from './../paymentparameter/paymentparameter.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  { path: '', component: PaymentparameterComponent, data: { title: 'paymentsetupparm' } },
];

export const PaymentParameterRoutes = RouterModule.forChild(routes);
