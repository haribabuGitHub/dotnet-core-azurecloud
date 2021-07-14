import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TempAccessComponent } from './temp-access.component';

describe('TempAccessComponent', () => {
  let component: TempAccessComponent;
  let fixture: ComponentFixture<TempAccessComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TempAccessComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TempAccessComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
