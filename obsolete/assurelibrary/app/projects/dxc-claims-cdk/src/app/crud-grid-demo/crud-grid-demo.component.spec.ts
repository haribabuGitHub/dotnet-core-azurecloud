import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CrudGridDemoComponent } from './crud-grid-demo.component';

describe('CrudGridDemoComponent', () => {
  let component: CrudGridDemoComponent;
  let fixture: ComponentFixture<CrudGridDemoComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CrudGridDemoComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CrudGridDemoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
