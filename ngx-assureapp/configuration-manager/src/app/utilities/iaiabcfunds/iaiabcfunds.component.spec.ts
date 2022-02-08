import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IaiabcfundsComponent } from './iaiabcfunds.component';

describe('IaiabcfundsComponent', () => {
  let component: IaiabcfundsComponent;
  let fixture: ComponentFixture<IaiabcfundsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ IaiabcfundsComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(IaiabcfundsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
