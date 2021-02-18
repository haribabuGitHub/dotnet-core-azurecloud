import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentparameterComponent } from './paymentparameter.component';

describe('PaymentparameterComponent', () => {
  let component: PaymentparameterComponent;
  let fixture: ComponentFixture<PaymentparameterComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PaymentparameterComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PaymentparameterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
