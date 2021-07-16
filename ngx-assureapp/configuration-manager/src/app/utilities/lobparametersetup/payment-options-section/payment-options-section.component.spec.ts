import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentOptionsSectionComponent } from './payment-options-section.component';

describe('PaymentOptionsSectionComponent', () => {
  let component: PaymentOptionsSectionComponent;
  let fixture: ComponentFixture<PaymentOptionsSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PaymentOptionsSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PaymentOptionsSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
