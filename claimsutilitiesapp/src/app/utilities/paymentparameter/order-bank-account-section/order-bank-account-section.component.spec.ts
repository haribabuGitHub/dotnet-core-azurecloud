import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderBankAcoountSectionComponent } from './order-bank-account-section.component';

describe('OrderBankAcoountSectionComponent', () => {
  let component: OrderBankAcoountSectionComponent;
  let fixture: ComponentFixture<OrderBankAcoountSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OrderBankAcoountSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OrderBankAcoountSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
