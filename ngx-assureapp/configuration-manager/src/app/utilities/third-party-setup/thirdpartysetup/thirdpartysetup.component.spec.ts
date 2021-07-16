import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ThirdpartysetupComponent } from './thirdpartysetup.component';

describe('ThirdpartysetupComponent', () => {
  let component: ThirdpartysetupComponent;
  let fixture: ComponentFixture<ThirdpartysetupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ThirdpartysetupComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ThirdpartysetupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
