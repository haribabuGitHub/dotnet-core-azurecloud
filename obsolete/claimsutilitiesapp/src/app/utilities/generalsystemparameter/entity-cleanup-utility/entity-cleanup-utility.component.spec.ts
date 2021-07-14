import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EntityCleanupUtilityComponent } from './entity-cleanup-utility.component';

describe('EntityCleanupUtilityComponent', () => {
  let component: EntityCleanupUtilityComponent;
  let fixture: ComponentFixture<EntityCleanupUtilityComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EntityCleanupUtilityComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EntityCleanupUtilityComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
