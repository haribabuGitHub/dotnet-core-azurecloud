import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentNotificationSectionComponent } from './payment-notification-section.component';

describe('PaymentNotificationSectionComponent', () => {
  let component: PaymentNotificationSectionComponent;
  let fixture: ComponentFixture<PaymentNotificationSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PaymentNotificationSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PaymentNotificationSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
