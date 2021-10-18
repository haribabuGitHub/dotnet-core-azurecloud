import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExchangeratesetupComponent } from './exchangeratesetup.component';

describe('ExchangeratesetupComponent', () => {
  let component: ExchangeratesetupComponent;
  let fixture: ComponentFixture<ExchangeratesetupComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ExchangeratesetupComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ExchangeratesetupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
