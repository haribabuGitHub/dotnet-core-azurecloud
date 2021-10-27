import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WorklossrestrictionsComponent } from './worklossrestrictions.component';

describe('WorklossrestrictionsComponent', () => {
  let component: WorklossrestrictionsComponent;
  let fixture: ComponentFixture<WorklossrestrictionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WorklossrestrictionsComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WorklossrestrictionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
